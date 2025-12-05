namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4889 =
    | Foo of Foo4888
    | Bar

[<RequireQualifiedAccess>]
module Foo4889 =
    let foo: Foo4889 = Foo4889.Foo Foo4888.foo

    let tryGetFoo (foo: Foo4889) : Foo4888 option =
        match foo with
        | Foo4889.Foo foo -> Some foo
        | Foo4889.Bar -> None
