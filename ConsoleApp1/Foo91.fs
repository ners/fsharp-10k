namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo91 =
    | Foo of Foo90
    | Bar

[<RequireQualifiedAccess>]
module Foo91 =
    let foo: Foo91 = Foo91.Foo Foo90.foo

    let tryGetFoo (foo: Foo91) : Foo90 option =
        match foo with
        | Foo91.Foo foo -> Some foo
        | Foo91.Bar -> None
