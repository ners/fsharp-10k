namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4704 = Foo of Foo4703 | Bar

[<RequireQualifiedAccess>]
module Foo4704 =
    let foo: Foo4704 = Foo4704.Foo Foo4703.foo
