namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8207 = Foo of Foo8206 | Bar

[<RequireQualifiedAccess>]
module Foo8207 =
    let foo: Foo8207 = Foo8207.Foo Foo8206.foo
