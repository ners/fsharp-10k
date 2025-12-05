namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8304 =
    | Foo of Foo8303
    | Bar

[<RequireQualifiedAccess>]
module Foo8304 =
    let foo: Foo8304 = Foo8304.Foo Foo8303.foo

    let tryGetFoo (foo: Foo8304) : Foo8303 option =
        match foo with
        | Foo8304.Foo foo -> Some foo
        | Foo8304.Bar -> None
