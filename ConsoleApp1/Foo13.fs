namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo13 =
    | Foo of Foo12
    | Bar

[<RequireQualifiedAccess>]
module Foo13 =
    let foo: Foo13 = Foo13.Foo Foo12.foo

    let tryGetFoo (foo: Foo13) : Foo12 option =
        match foo with
        | Foo13.Foo foo -> Some foo
        | Foo13.Bar -> None
