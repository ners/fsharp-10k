namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8327 =
    | Foo of Foo8326
    | Bar

[<RequireQualifiedAccess>]
module Foo8327 =
    let foo: Foo8327 = Foo8327.Foo Foo8326.foo

    let tryGetFoo (foo: Foo8327) : Foo8326 option =
        match foo with
        | Foo8327.Foo foo -> Some foo
        | Foo8327.Bar -> None
