namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1308 =
    | Foo of Foo1307
    | Bar

[<RequireQualifiedAccess>]
module Foo1308 =
    let foo: Foo1308 = Foo1308.Foo Foo1307.foo

    let tryGetFoo (foo: Foo1308) : Foo1307 option =
        match foo with
        | Foo1308.Foo foo -> Some foo
        | Foo1308.Bar -> None
