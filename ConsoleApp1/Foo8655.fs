namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8655 = Foo of Foo8654 | Bar

[<RequireQualifiedAccess>]
module Foo8655 =
    let foo: Foo8655 = Foo8655.Foo Foo8654.foo
