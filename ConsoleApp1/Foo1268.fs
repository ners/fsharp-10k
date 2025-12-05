namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1268 =
    | Foo of Foo1267
    | Bar

[<RequireQualifiedAccess>]
module Foo1268 =
    let foo: Foo1268 = Foo1268.Foo Foo1267.foo

    let tryGetFoo (foo: Foo1268) : Foo1267 option =
        match foo with
        | Foo1268.Foo foo -> Some foo
        | Foo1268.Bar -> None
