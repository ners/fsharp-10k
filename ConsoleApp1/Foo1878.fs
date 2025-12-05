namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1878 =
    | Foo of Foo1877
    | Bar

[<RequireQualifiedAccess>]
module Foo1878 =
    let foo: Foo1878 = Foo1878.Foo Foo1877.foo

    let tryGetFoo (foo: Foo1878) : Foo1877 option =
        match foo with
        | Foo1878.Foo foo -> Some foo
        | Foo1878.Bar -> None
