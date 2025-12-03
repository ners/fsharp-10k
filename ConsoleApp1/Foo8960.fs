namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8960 = Foo of Foo8959 | Bar

[<RequireQualifiedAccess>]
module Foo8960 =
    let foo: Foo8960 = Foo8960.Foo Foo8959.foo
