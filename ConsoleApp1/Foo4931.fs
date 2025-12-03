namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4931 = Foo of Foo4930 | Bar

[<RequireQualifiedAccess>]
module Foo4931 =
    let foo: Foo4931 = Foo4931.Foo Foo4930.foo
