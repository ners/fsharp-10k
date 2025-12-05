namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1328 =
    | Foo of Foo1327
    | Bar

[<RequireQualifiedAccess>]
module Foo1328 =
    let foo: Foo1328 = Foo1328.Foo Foo1327.foo

    let tryGetFoo (foo: Foo1328) : Foo1327 option =
        match foo with
        | Foo1328.Foo foo -> Some foo
        | Foo1328.Bar -> None
