namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8936 =
    | Foo of Foo8935
    | Bar

[<RequireQualifiedAccess>]
module Foo8936 =
    let foo: Foo8936 = Foo8936.Foo Foo8935.foo

    let tryGetFoo (foo: Foo8936) : Foo8935 option =
        match foo with
        | Foo8936.Foo foo -> Some foo
        | Foo8936.Bar -> None
