namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1245 =
    | Foo of Foo1244
    | Bar

[<RequireQualifiedAccess>]
module Foo1245 =
    let foo: Foo1245 = Foo1245.Foo Foo1244.foo

    let tryGetFoo (foo: Foo1245) : Foo1244 option =
        match foo with
        | Foo1245.Foo foo -> Some foo
        | Foo1245.Bar -> None
