namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8145 =
    | Foo of Foo8144
    | Bar

[<RequireQualifiedAccess>]
module Foo8145 =
    let foo: Foo8145 = Foo8145.Foo Foo8144.foo

    let tryGetFoo (foo: Foo8145) : Foo8144 option =
        match foo with
        | Foo8145.Foo foo -> Some foo
        | Foo8145.Bar -> None
