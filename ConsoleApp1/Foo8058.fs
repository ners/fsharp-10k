namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8058 = Foo of Foo8057 | Bar

[<RequireQualifiedAccess>]
module Foo8058 =
    let foo: Foo8058 = Foo8058.Foo Foo8057.foo
