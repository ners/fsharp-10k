namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8475 =
    | Foo of Foo8474
    | Bar

[<RequireQualifiedAccess>]
module Foo8475 =
    let foo: Foo8475 = Foo8475.Foo Foo8474.foo

    let tryGetFoo (foo: Foo8475) : Foo8474 option =
        match foo with
        | Foo8475.Foo foo -> Some foo
        | Foo8475.Bar -> None
