namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4227 = Foo of Foo4226 | Bar

[<RequireQualifiedAccess>]
module Foo4227 =
    let foo: Foo4227 = Foo4227.Foo Foo4226.foo
