namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8233 =
    | Foo of Foo8232
    | Bar

[<RequireQualifiedAccess>]
module Foo8233 =
    let foo: Foo8233 = Foo8233.Foo Foo8232.foo

    let tryGetFoo (foo: Foo8233) : Foo8232 option =
        match foo with
        | Foo8233.Foo foo -> Some foo
        | Foo8233.Bar -> None
