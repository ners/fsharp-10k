namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1605 =
    | Foo of Foo1604
    | Bar

[<RequireQualifiedAccess>]
module Foo1605 =
    let foo: Foo1605 = Foo1605.Foo Foo1604.foo

    let tryGetFoo (foo: Foo1605) : Foo1604 option =
        match foo with
        | Foo1605.Foo foo -> Some foo
        | Foo1605.Bar -> None
