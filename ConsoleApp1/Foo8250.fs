namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8250 =
    | Foo of Foo8249
    | Bar

[<RequireQualifiedAccess>]
module Foo8250 =
    let foo: Foo8250 = Foo8250.Foo Foo8249.foo

    let tryGetFoo (foo: Foo8250) : Foo8249 option =
        match foo with
        | Foo8250.Foo foo -> Some foo
        | Foo8250.Bar -> None
