namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1346 =
    | Foo of Foo1345
    | Bar

[<RequireQualifiedAccess>]
module Foo1346 =
    let foo: Foo1346 = Foo1346.Foo Foo1345.foo

    let tryGetFoo (foo: Foo1346) : Foo1345 option =
        match foo with
        | Foo1346.Foo foo -> Some foo
        | Foo1346.Bar -> None
