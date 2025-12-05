namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1084 =
    | Foo of Foo1083
    | Bar

[<RequireQualifiedAccess>]
module Foo1084 =
    let foo: Foo1084 = Foo1084.Foo Foo1083.foo

    let tryGetFoo (foo: Foo1084) : Foo1083 option =
        match foo with
        | Foo1084.Foo foo -> Some foo
        | Foo1084.Bar -> None
