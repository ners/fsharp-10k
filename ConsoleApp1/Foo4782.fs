namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4782 =
    | Foo of Foo4781
    | Bar

[<RequireQualifiedAccess>]
module Foo4782 =
    let foo: Foo4782 = Foo4782.Foo Foo4781.foo

    let tryGetFoo (foo: Foo4782) : Foo4781 option =
        match foo with
        | Foo4782.Foo foo -> Some foo
        | Foo4782.Bar -> None
