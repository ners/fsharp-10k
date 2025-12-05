namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6064 =
    | Foo of Foo6063
    | Bar

[<RequireQualifiedAccess>]
module Foo6064 =
    let foo: Foo6064 = Foo6064.Foo Foo6063.foo

    let tryGetFoo (foo: Foo6064) : Foo6063 option =
        match foo with
        | Foo6064.Foo foo -> Some foo
        | Foo6064.Bar -> None
