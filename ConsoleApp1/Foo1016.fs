namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1016 =
    | Foo of Foo1015
    | Bar

[<RequireQualifiedAccess>]
module Foo1016 =
    let foo: Foo1016 = Foo1016.Foo Foo1015.foo

    let tryGetFoo (foo: Foo1016) : Foo1015 option =
        match foo with
        | Foo1016.Foo foo -> Some foo
        | Foo1016.Bar -> None
