namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8064 =
    | Foo of Foo8063
    | Bar

[<RequireQualifiedAccess>]
module Foo8064 =
    let foo: Foo8064 = Foo8064.Foo Foo8063.foo

    let tryGetFoo (foo: Foo8064) : Foo8063 option =
        match foo with
        | Foo8064.Foo foo -> Some foo
        | Foo8064.Bar -> None
