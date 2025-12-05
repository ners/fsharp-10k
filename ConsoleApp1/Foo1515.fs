namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1515 =
    | Foo of Foo1514
    | Bar

[<RequireQualifiedAccess>]
module Foo1515 =
    let foo: Foo1515 = Foo1515.Foo Foo1514.foo

    let tryGetFoo (foo: Foo1515) : Foo1514 option =
        match foo with
        | Foo1515.Foo foo -> Some foo
        | Foo1515.Bar -> None
