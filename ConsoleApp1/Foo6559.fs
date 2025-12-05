namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6559 =
    | Foo of Foo6558
    | Bar

[<RequireQualifiedAccess>]
module Foo6559 =
    let foo: Foo6559 = Foo6559.Foo Foo6558.foo

    let tryGetFoo (foo: Foo6559) : Foo6558 option =
        match foo with
        | Foo6559.Foo foo -> Some foo
        | Foo6559.Bar -> None
