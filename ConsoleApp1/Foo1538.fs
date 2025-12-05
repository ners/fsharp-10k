namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1538 =
    | Foo of Foo1537
    | Bar

[<RequireQualifiedAccess>]
module Foo1538 =
    let foo: Foo1538 = Foo1538.Foo Foo1537.foo

    let tryGetFoo (foo: Foo1538) : Foo1537 option =
        match foo with
        | Foo1538.Foo foo -> Some foo
        | Foo1538.Bar -> None
