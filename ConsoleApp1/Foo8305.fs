namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8305 =
    | Foo of Foo8304
    | Bar

[<RequireQualifiedAccess>]
module Foo8305 =
    let foo: Foo8305 = Foo8305.Foo Foo8304.foo

    let tryGetFoo (foo: Foo8305) : Foo8304 option =
        match foo with
        | Foo8305.Foo foo -> Some foo
        | Foo8305.Bar -> None
