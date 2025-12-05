namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1290 =
    | Foo of Foo1289
    | Bar

[<RequireQualifiedAccess>]
module Foo1290 =
    let foo: Foo1290 = Foo1290.Foo Foo1289.foo

    let tryGetFoo (foo: Foo1290) : Foo1289 option =
        match foo with
        | Foo1290.Foo foo -> Some foo
        | Foo1290.Bar -> None
