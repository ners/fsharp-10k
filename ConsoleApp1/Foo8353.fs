namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8353 = Foo of Foo8352 | Bar

[<RequireQualifiedAccess>]
module Foo8353 =
    let foo: Foo8353 = Foo8353.Foo Foo8352.foo
