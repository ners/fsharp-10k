namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1230 =
    | Foo of Foo1229
    | Bar

[<RequireQualifiedAccess>]
module Foo1230 =
    let foo: Foo1230 = Foo1230.Foo Foo1229.foo

    let tryGetFoo (foo: Foo1230) : Foo1229 option =
        match foo with
        | Foo1230.Foo foo -> Some foo
        | Foo1230.Bar -> None
