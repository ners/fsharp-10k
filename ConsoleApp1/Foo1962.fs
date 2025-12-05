namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1962 =
    | Foo of Foo1961
    | Bar

[<RequireQualifiedAccess>]
module Foo1962 =
    let foo: Foo1962 = Foo1962.Foo Foo1961.foo

    let tryGetFoo (foo: Foo1962) : Foo1961 option =
        match foo with
        | Foo1962.Foo foo -> Some foo
        | Foo1962.Bar -> None
