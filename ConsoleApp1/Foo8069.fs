namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8069 =
    | Foo of Foo8068
    | Bar

[<RequireQualifiedAccess>]
module Foo8069 =
    let foo: Foo8069 = Foo8069.Foo Foo8068.foo

    let tryGetFoo (foo: Foo8069) : Foo8068 option =
        match foo with
        | Foo8069.Foo foo -> Some foo
        | Foo8069.Bar -> None
