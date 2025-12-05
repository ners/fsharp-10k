namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8332 =
    | Foo of Foo8331
    | Bar

[<RequireQualifiedAccess>]
module Foo8332 =
    let foo: Foo8332 = Foo8332.Foo Foo8331.foo

    let tryGetFoo (foo: Foo8332) : Foo8331 option =
        match foo with
        | Foo8332.Foo foo -> Some foo
        | Foo8332.Bar -> None
