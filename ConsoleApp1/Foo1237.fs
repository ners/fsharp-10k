namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1237 =
    | Foo of Foo1236
    | Bar

[<RequireQualifiedAccess>]
module Foo1237 =
    let foo: Foo1237 = Foo1237.Foo Foo1236.foo

    let tryGetFoo (foo: Foo1237) : Foo1236 option =
        match foo with
        | Foo1237.Foo foo -> Some foo
        | Foo1237.Bar -> None
