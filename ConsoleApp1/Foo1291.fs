namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1291 =
    | Foo of Foo1290
    | Bar

[<RequireQualifiedAccess>]
module Foo1291 =
    let foo: Foo1291 = Foo1291.Foo Foo1290.foo

    let tryGetFoo (foo: Foo1291) : Foo1290 option =
        match foo with
        | Foo1291.Foo foo -> Some foo
        | Foo1291.Bar -> None
