namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1192 =
    | Foo of Foo1191
    | Bar

[<RequireQualifiedAccess>]
module Foo1192 =
    let foo: Foo1192 = Foo1192.Foo Foo1191.foo

    let tryGetFoo (foo: Foo1192) : Foo1191 option =
        match foo with
        | Foo1192.Foo foo -> Some foo
        | Foo1192.Bar -> None
