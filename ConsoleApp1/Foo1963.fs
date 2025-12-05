namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1963 =
    | Foo of Foo1962
    | Bar

[<RequireQualifiedAccess>]
module Foo1963 =
    let foo: Foo1963 = Foo1963.Foo Foo1962.foo

    let tryGetFoo (foo: Foo1963) : Foo1962 option =
        match foo with
        | Foo1963.Foo foo -> Some foo
        | Foo1963.Bar -> None
