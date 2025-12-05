namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1322 =
    | Foo of Foo1321
    | Bar

[<RequireQualifiedAccess>]
module Foo1322 =
    let foo: Foo1322 = Foo1322.Foo Foo1321.foo

    let tryGetFoo (foo: Foo1322) : Foo1321 option =
        match foo with
        | Foo1322.Foo foo -> Some foo
        | Foo1322.Bar -> None
