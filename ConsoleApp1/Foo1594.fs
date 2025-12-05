namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1594 =
    | Foo of Foo1593
    | Bar

[<RequireQualifiedAccess>]
module Foo1594 =
    let foo: Foo1594 = Foo1594.Foo Foo1593.foo

    let tryGetFoo (foo: Foo1594) : Foo1593 option =
        match foo with
        | Foo1594.Foo foo -> Some foo
        | Foo1594.Bar -> None
