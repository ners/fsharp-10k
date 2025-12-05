namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1398 =
    | Foo of Foo1397
    | Bar

[<RequireQualifiedAccess>]
module Foo1398 =
    let foo: Foo1398 = Foo1398.Foo Foo1397.foo

    let tryGetFoo (foo: Foo1398) : Foo1397 option =
        match foo with
        | Foo1398.Foo foo -> Some foo
        | Foo1398.Bar -> None
