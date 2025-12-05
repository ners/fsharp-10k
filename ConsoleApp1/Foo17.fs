namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo17 =
    | Foo of Foo16
    | Bar

[<RequireQualifiedAccess>]
module Foo17 =
    let foo: Foo17 = Foo17.Foo Foo16.foo

    let tryGetFoo (foo: Foo17) : Foo16 option =
        match foo with
        | Foo17.Foo foo -> Some foo
        | Foo17.Bar -> None
