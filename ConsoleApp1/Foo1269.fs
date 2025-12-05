namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1269 =
    | Foo of Foo1268
    | Bar

[<RequireQualifiedAccess>]
module Foo1269 =
    let foo: Foo1269 = Foo1269.Foo Foo1268.foo

    let tryGetFoo (foo: Foo1269) : Foo1268 option =
        match foo with
        | Foo1269.Foo foo -> Some foo
        | Foo1269.Bar -> None
