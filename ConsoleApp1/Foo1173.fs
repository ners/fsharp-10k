namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1173 =
    | Foo of Foo1172
    | Bar

[<RequireQualifiedAccess>]
module Foo1173 =
    let foo: Foo1173 = Foo1173.Foo Foo1172.foo

    let tryGetFoo (foo: Foo1173) : Foo1172 option =
        match foo with
        | Foo1173.Foo foo -> Some foo
        | Foo1173.Bar -> None
