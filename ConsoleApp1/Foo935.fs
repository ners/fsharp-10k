namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo935 =
    | Foo of Foo934
    | Bar

[<RequireQualifiedAccess>]
module Foo935 =
    let foo: Foo935 = Foo935.Foo Foo934.foo

    let tryGetFoo (foo: Foo935) : Foo934 option =
        match foo with
        | Foo935.Foo foo -> Some foo
        | Foo935.Bar -> None
