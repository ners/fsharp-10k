namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5936 =
    | Foo of Foo5935
    | Bar

[<RequireQualifiedAccess>]
module Foo5936 =
    let foo: Foo5936 = Foo5936.Foo Foo5935.foo

    let tryGetFoo (foo: Foo5936) : Foo5935 option =
        match foo with
        | Foo5936.Foo foo -> Some foo
        | Foo5936.Bar -> None
