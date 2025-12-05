namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1345 =
    | Foo of Foo1344
    | Bar

[<RequireQualifiedAccess>]
module Foo1345 =
    let foo: Foo1345 = Foo1345.Foo Foo1344.foo

    let tryGetFoo (foo: Foo1345) : Foo1344 option =
        match foo with
        | Foo1345.Foo foo -> Some foo
        | Foo1345.Bar -> None
