namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1386 =
    | Foo of Foo1385
    | Bar

[<RequireQualifiedAccess>]
module Foo1386 =
    let foo: Foo1386 = Foo1386.Foo Foo1385.foo

    let tryGetFoo (foo: Foo1386) : Foo1385 option =
        match foo with
        | Foo1386.Foo foo -> Some foo
        | Foo1386.Bar -> None
