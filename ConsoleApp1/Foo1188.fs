namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1188 =
    | Foo of Foo1187
    | Bar

[<RequireQualifiedAccess>]
module Foo1188 =
    let foo: Foo1188 = Foo1188.Foo Foo1187.foo

    let tryGetFoo (foo: Foo1188) : Foo1187 option =
        match foo with
        | Foo1188.Foo foo -> Some foo
        | Foo1188.Bar -> None
