namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1327 =
    | Foo of Foo1326
    | Bar

[<RequireQualifiedAccess>]
module Foo1327 =
    let foo: Foo1327 = Foo1327.Foo Foo1326.foo

    let tryGetFoo (foo: Foo1327) : Foo1326 option =
        match foo with
        | Foo1327.Foo foo -> Some foo
        | Foo1327.Bar -> None
