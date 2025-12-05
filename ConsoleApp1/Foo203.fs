namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo203 =
    | Foo of Foo202
    | Bar

[<RequireQualifiedAccess>]
module Foo203 =
    let foo: Foo203 = Foo203.Foo Foo202.foo

    let tryGetFoo (foo: Foo203) : Foo202 option =
        match foo with
        | Foo203.Foo foo -> Some foo
        | Foo203.Bar -> None
