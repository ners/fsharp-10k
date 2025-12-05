namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1606 =
    | Foo of Foo1605
    | Bar

[<RequireQualifiedAccess>]
module Foo1606 =
    let foo: Foo1606 = Foo1606.Foo Foo1605.foo

    let tryGetFoo (foo: Foo1606) : Foo1605 option =
        match foo with
        | Foo1606.Foo foo -> Some foo
        | Foo1606.Bar -> None
