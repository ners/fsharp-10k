namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8935 =
    | Foo of Foo8934
    | Bar

[<RequireQualifiedAccess>]
module Foo8935 =
    let foo: Foo8935 = Foo8935.Foo Foo8934.foo

    let tryGetFoo (foo: Foo8935) : Foo8934 option =
        match foo with
        | Foo8935.Foo foo -> Some foo
        | Foo8935.Bar -> None
