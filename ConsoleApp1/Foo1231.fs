namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1231 =
    | Foo of Foo1230
    | Bar

[<RequireQualifiedAccess>]
module Foo1231 =
    let foo: Foo1231 = Foo1231.Foo Foo1230.foo

    let tryGetFoo (foo: Foo1231) : Foo1230 option =
        match foo with
        | Foo1231.Foo foo -> Some foo
        | Foo1231.Bar -> None
