namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6617 =
    | Foo of Foo6616
    | Bar

[<RequireQualifiedAccess>]
module Foo6617 =
    let foo: Foo6617 = Foo6617.Foo Foo6616.foo

    let tryGetFoo (foo: Foo6617) : Foo6616 option =
        match foo with
        | Foo6617.Foo foo -> Some foo
        | Foo6617.Bar -> None
