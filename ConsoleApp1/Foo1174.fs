namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1174 =
    | Foo of Foo1173
    | Bar

[<RequireQualifiedAccess>]
module Foo1174 =
    let foo: Foo1174 = Foo1174.Foo Foo1173.foo

    let tryGetFoo (foo: Foo1174) : Foo1173 option =
        match foo with
        | Foo1174.Foo foo -> Some foo
        | Foo1174.Bar -> None
