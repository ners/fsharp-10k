namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8234 =
    | Foo of Foo8233
    | Bar

[<RequireQualifiedAccess>]
module Foo8234 =
    let foo: Foo8234 = Foo8234.Foo Foo8233.foo

    let tryGetFoo (foo: Foo8234) : Foo8233 option =
        match foo with
        | Foo8234.Foo foo -> Some foo
        | Foo8234.Bar -> None
