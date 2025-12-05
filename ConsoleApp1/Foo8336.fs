namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8336 =
    | Foo of Foo8335
    | Bar

[<RequireQualifiedAccess>]
module Foo8336 =
    let foo: Foo8336 = Foo8336.Foo Foo8335.foo

    let tryGetFoo (foo: Foo8336) : Foo8335 option =
        match foo with
        | Foo8336.Foo foo -> Some foo
        | Foo8336.Bar -> None
